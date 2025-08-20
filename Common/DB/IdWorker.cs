using System;

namespace Server.Common
{
    /// <summary>
    /// 雪花ID生成器
    /// </summary>
    public class IdWorker : Singleton<IdWorker>
    {

        // 起始时间戳（2015年1月1日 00:00:00 AM）的毫秒数。
        private const long Twepoch = 1420070400000L;

        // 工作机器ID所占的位数。
        private const int WorkerIdBits = 5;

        // 数据中心ID所占的位数。
        private const int DatacenterIdBits = 5;

        // 序列号所占的位数。
        private const int SequenceBits = 12;

        // 最大工作机器ID。
        private const long MaxWorkerId = -1L ^ (-1L << WorkerIdBits);

        // 最大数据中心ID。
        private const long MaxDatacenterId = -1L ^ (-1L << DatacenterIdBits);

        // 时间戳左移位数。
        private const int TimestampLeftShift = SequenceBits + WorkerIdBits + DatacenterIdBits;

        // 数据中心ID左移位数。
        private const int DatacenterIdShift = SequenceBits + WorkerIdBits;

        // 工作机器ID左移位数。
        private const int WorkerIdShift = SequenceBits;

        // 序列号掩码。
        private const long SequenceMask = -1L ^ (-1L << SequenceBits);

        private readonly long _workerId;
        private readonly long _datacenterId;
        private long _sequence = 0L;
        private long _lastTimestamp = -1L;



        /// <summary>
        /// 初始化 <see cref="IdGenerator"/> 类的新实例。
        /// </summary>
        /// <param name="workerId">工作机器ID。</param>
        /// <param name="datacenterId">数据中心ID。</param>
        public IdWorker()
        {
            long workerId = 1;

            long datacenterId = 1;
            if (workerId > MaxWorkerId || workerId < 0)
            {
                throw new ArgumentException($"工作机器ID必须在0到{MaxWorkerId}之间。");
            }

            if (datacenterId > MaxDatacenterId || datacenterId < 0)
            {
                throw new ArgumentException($"数据中心ID必须在0到{MaxDatacenterId}之间。");
            }

            _workerId = workerId;
            _datacenterId = datacenterId;
        }

        /// <summary>
        /// 获取ID生成器的单例实例。
        /// </summary>


        /// <summary>
        /// 生成下一个唯一的ID。
        /// </summary>
        /// <returns>下一个唯一的ID。</returns>
        public long NextId()
        {
            lock (_lock)
            {
                long timestamp = TimeGen();

                if (timestamp < _lastTimestamp)
                {
                    throw new Exception("时钟回拨。拒绝为" + (_lastTimestamp - timestamp) + "毫秒生成ID。");
                }

                if (_lastTimestamp == timestamp)
                {
                    _sequence = (_sequence + 1) & SequenceMask;
                    if (_sequence == 0)
                    {
                        timestamp = TilNextMillis(_lastTimestamp);
                    }
                }
                else
                {
                    _sequence = 0L;
                }

                _lastTimestamp = timestamp;

                return ((timestamp - Twepoch) << TimestampLeftShift) |
                       (_datacenterId << DatacenterIdShift) |
                       (_workerId << WorkerIdShift) |
                       _sequence;
            }
        }

        private long TilNextMillis(long lastTimestamp)
        {
            long timestamp = TimeGen();
            while (timestamp <= lastTimestamp)
            {
                timestamp = TimeGen();
            }
            return timestamp;
        }

        private long TimeGen()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
        }
    }
}
