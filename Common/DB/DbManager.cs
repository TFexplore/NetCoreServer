using System;
using System.Linq;
using System.Reflection;
using SqlSugar;

namespace Server.Common
{
    public class DbManager : Singleton<DbManager>, IDisposable
    {
        private readonly object _lock = new object();
        private ISqlSugarClient _client;
        private string _connectionString;
        private DbType _dbType;
        private string _configId;

        public DbType DbType
        {
            get => _dbType;
            set
            {
                if (_dbType != value)
                {
                    _dbType = value;
                    ResetClient();
                }
            }
        }

        public string ConnectionString
        {
            get => _connectionString;
            set
            {
                if (_connectionString != value)
                {
                    _connectionString = value;
                    _configId = GenerateConfigId(_connectionString, _dbType);
                    ResetClient();
                }
            }
        }

        public ISqlSugarClient Client
        {
            get
            {
                if (_client == null)
                {
                    lock (_lock)
                    {
                        if (_client == null)
                        {
                            _client = CreateClient();
                        }
                    }
                }
                return _client;
            }
        }

        public DbManager()
        {
            // 默认连接字符串和类型
            _dbType = DbType.SqlServer;
            _connectionString = "server=(localdb)\\MSSQLLocalDB;database=aaa";
            _configId = GenerateConfigId(_connectionString, _dbType);
        }

        private ISqlSugarClient CreateClient()
        {
            var config = new ConnectionConfig
            {
                ConnectionString = _connectionString,
                DbType = _dbType,
                IsAutoCloseConnection = true,
                ConfigId = _configId,
                MoreSettings = new ConnMoreSettings { DisableNvarchar = false },
                ConfigureExternalServices = new ConfigureExternalServices
                {
                    EntityService = (type, column) => column.DbColumnName = UtilMethods.ToUnderLine(column.DbColumnName),
                    EntityNameService = (type, table) => table.DbTableName = UtilMethods.ToUnderLine(table.DbTableName)
                }
            };
            return new SqlSugarClient(config);
        }

        private void ResetClient()
        {
            lock (_lock)
            {
                _client?.Dispose();
                _client = null;
            }
        }

        private string GenerateConfigId(string connStr, DbType dbType)
        {
            // 保证唯一性
            return $"{dbType}_{connStr.GetHashCode()}";
        }

        public void Init(string nameSpace)
        {
            try
            {
                if (Client.DbMaintenance.CreateDatabase())
                {
                    var list = Client.DbMaintenance.GetTableInfoList();
                    var types = Assembly.GetExecutingAssembly().GetTypes()
                          .Where(t => t.Namespace != null && t.Namespace.StartsWith(nameSpace) && t.IsClass && t.IsPublic)
                        .ToArray();
                    types = types.Where(i => !list.Any(j => j.Name.Contains(i.Name))).ToArray();
                    Client.CodeFirst.SetStringDefaultLength(200).InitTables(types);
                }
            }
            catch (Exception ex)
            {
                Logger.log(ex, "DbManager");
            }
        }

        public void Dispose()
        {
            _client?.Dispose();
            _client = null;
        }
    }
}