using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StaticKeyWord_
{
    internal class DatabaseConnection
    {
        private static DatabaseConnection? instance = null;
        private static object _lock = new();
        public static DatabaseConnection GetInstance()
        {
            //if(instance == null)
            //{
            //    instance = new DatabaseConnection();
            //    instance.getConnect();
            //    //chỉ getConnect 1 lần khi lần đầu tiên gọi tới DataBaseConnection
            //    //hàm này sẽ k đúng trong nhiều luồng truy cập cùng lúc để tránh tạo nhiều lần ta phải làm cách khác
            //    vd khi ta đang chạy và cùng lúc khác có 1 tab khác đang chạy thì có thể nó sẽ tạo hai instance cùng lúc
            //    nhưng cuối cùng ta cũng chỉ sử dụng 1 cái instance duy nhất
            //}
            //return instance;

            //ta dùng lock
            lock (_lock) ;//nếu có một thresh đang chạy rồi thì đoạn code đó sẽ bị lock
                          //cho tới khi khối code đó chạy xog
            //tránh tạo nhiều instance
            if (instance == null)
            {
                instance = new DatabaseConnection();
                instance.getConnect();
            }
            return instance;

        }

        private void getConnect()
        {
            throw new NotImplementedException();
        }
    }
}
