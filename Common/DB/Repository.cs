using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SqlSugar;

namespace Server.Common
{
    //public partial class Repository:<T> : IRepository<T> where T : class, new()
    public partial class Repository<T> where T : class, new()
    {

        public ISqlSugarClient Context { get; set; }

        public IAdo Ado { get; set; }

        public Repository()
        {
            Context = DbManager.Instance.Client;
           Ado = Context.Ado;
        }
    }

    //规范，所有返回集合都不为空
    public partial class Repository<T>
    {      
        public int GetList(out List<T> list, Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    list = Context.Queryable<T>().ToList();
                    return list.Count;
                }
                else
                {
                    list = Context.Queryable<T>().Where(whereExpression).ToList();
                    return list.Count;
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                list = new List<T>();
                return 0;
            }
        }
        public T GetEntity(Expression<Func<T, bool>> whereExpression = null)
        {
            T t=null;
            try
            {
                if (whereExpression == null)
                {
                    t = Context.Queryable<T>().First();
                    return t;
                }
                else
                {
                    t = Context.Queryable<T>().First(whereExpression);
                    return t;
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
               
                return t;
            }
        }

        public int Count(Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return Context.Queryable<T>().Count();
                }
                else
                {
                    return Context.Queryable<T>().Count(whereExpression);
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
        //默认删除所有,可传入条件进行删除
        public int Delete(Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return Context.Deleteable<T>(e => true).ExecuteCommand();
                }
                else
                {
                    return Context.Deleteable<T>(whereExpression).ExecuteCommand();

                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
        public int Delete(List<T> entitys)
        {
            try
            {

              return Context.Deleteable(entitys).ExecuteCommand();

                
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
        //根据主键更新
        public int Update(List<T> entity, Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return Context.Updateable(entity).ExecuteCommand();
                }
                else
                {
                    return Context.Updateable(entity).Where(whereExpression).ExecuteCommand();
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
        public int Update(T entity, Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return Context.Updateable(entity).ExecuteCommand();
                }
                else
                {
                    return Context.Updateable(entity).Where(whereExpression).ExecuteCommand();
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public int InsertOrUpdate(List<T> entitys)
        {
            try
            {
                //功能写法可以将插入和更新拆开,然后调用插入和更新独有特性
                var x = Context.Storageable(entitys).ToStorage();
                int ins = x.AsInsertable.ExecuteCommand();//不存在插入
                int upd = x.AsUpdateable.ExecuteCommand();//存在更新

                return (ins + upd);
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
        public int Insert(List<T> entity)
        {
            try
            {
                return Context.Insertable(entity).ExecuteCommand();
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
        public int Insert(T entity)
        {
            try
            {
                return Context.Insertable(entity).ExecuteCommand();
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
    }
    //异步方法
    public partial class Repository<T>
    {
        public async Task<int> GetListAsync(Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    var list = await Context.Queryable<T>().ToListAsync();
                    return list.Count;
                }
                else
                {
                    var list = await Context.Queryable<T>().Where(whereExpression).ToListAsync();
                    return list.Count;
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return await Context.Queryable<T>().CountAsync();
                }
                else
                {
                    return await Context.Queryable<T>().CountAsync(whereExpression);
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return await Context.Deleteable<T>(e => true).ExecuteCommandAsync();
                }
                else
                {
                    return await Context.Deleteable<T>(whereExpression).ExecuteCommandAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public async Task<int> DeleteAsync(List<T> entities)
        {
            try
            {
                return await Context.Deleteable(entities).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public async Task<int> UpdateAsync(List<T> entities, Expression<Func<T, bool>> whereExpression = null)
        {
            try
            {
                if (whereExpression == null)
                {
                    return await Context.Updateable(entities).IgnoreColumns(true).ExecuteCommandAsync();
                }
                else
                {
                    return await Context.Updateable(entities).Where(whereExpression).IgnoreColumns(true).ExecuteCommandAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public async Task<int> InsertOrUpdateAsync(List<T> entities)
        {
            try
            {
                var x = Context.Storageable(entities).ToStorage();
                int ins = await x.AsInsertable.ExecuteCommandAsync(); // 不存在插入
                int upd = await x.AsUpdateable.ExecuteCommandAsync(); // 存在更新

                return ins + upd;
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }

        public async Task<int> InsertAsync(List<T> entities)
        {
            try
            {
                return await Context.Insertable(entities).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                Logger.log(ex.ToString());
                return 0;
            }
        }
    }
}
