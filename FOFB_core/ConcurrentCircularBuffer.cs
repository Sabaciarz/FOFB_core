using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FOFB_core
{

    public class ConcurrentCircularBuffer
    {
        private readonly double[] _buffer;
        private readonly int _capacity;
        private int _head = 0; // where to assign new data entry
        private int _count = 0; // how many elements in buffor atm
        private readonly object _lock = new object();

        public ConcurrentCircularBuffer(int capacity)
        {
            _capacity = capacity;
            _buffer = new double[capacity];
        }

        // Adding new data - if full, oldest data gets reassigned
        public void Add(double value)
        {
            lock (_lock)
            {
                _buffer[_head] = value;
                _head = (_head + 1) % _capacity;

                if (_count < _capacity)
                {
                    _count++;
                }
            }
        }

        // Newest entry
        public bool TryGetLatest(out double latestValue)
        {
            lock (_lock)
            {
                if (_count == 0)
                {
                    latestValue = 0;
                    return false;
                }
                // Najnowszy element jest tuż przed indeksem 'head'
                int latestIndex = (_head - 1 + _capacity) % _capacity;
                latestValue = _buffer[latestIndex];
                return true;
            }
        }

        // X newest entries for observers
        public double[] GetLatestX(int x)
        {
            lock (_lock)
            {
                if (x > _count) return Array.Empty<double>();

                double[] result = new double[x];
                for (int i = 0; i < x; i++)
                {
                    int index = (_head - x + i + _capacity) % _capacity;
                    result[i] = _buffer[index];
                }
                return result;
            }
        }

        public int Count
        {
            get { lock (_lock) return _count; }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _head = 0;
                _count = 0;
            }
        }


    }

}
