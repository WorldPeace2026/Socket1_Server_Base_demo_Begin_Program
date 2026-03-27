using System;
using System.Net.Sockets;

namespace SocketServer
{
   
        public class ClientSession
        {
            public Socket socketD { get; set; } //这里是字典里面的socket，要怎么命名呢？
            public DateTime realTime { get; set; }
       
    }

    
}
