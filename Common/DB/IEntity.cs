using SqlSugar;

namespace Server.Common.DB
{
    public interface IEntity
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        long Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        DateTime UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        bool IsDeleted { get; set; }
    }

    public abstract class BaseEntity : IEntity
    {
        [SugarColumn(ColumnName = "Id", ColumnDescription = "主键Id", IsPrimaryKey = true, IsIdentity = false)]
        public virtual long Id { get; set; }
        [SugarColumn(ColumnDescription = "创建时间", IsOnlyIgnoreUpdate = true, IsNullable = true)]
        public virtual DateTime CreateTime { get; set; }
        [SugarColumn(ColumnDescription = "更新时间", IsOnlyIgnoreInsert = true, IsNullable = true)]
        public virtual DateTime UpdateTime { get; set; }
        [SugarColumn(ColumnDescription = "软删除", IsNullable = true)]
        public virtual bool IsDeleted { get; set; }
    }
}
