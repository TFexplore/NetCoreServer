using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Common
{
    public class Singleton<T> where T : class, new()
    {
        public static readonly object _lock = new object();
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new T();
                          
                        }
                    }
                }
                return _instance;
            }
        }

        protected Singleton() { }

          // 添加方法用于手动释放连接

        public void Init()
        {

        }

    }

}
