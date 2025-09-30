using Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Services
{
    public class Log : ILog
    {
        public Log()
        {

        }

        //Instancia unica a utilizar
        private static Log LogSingle;

        public static Log Getlog()
        {
            if (LogSingle == null)

                LogSingle = new Log();
                return LogSingle;
        }

        void ILog.LogInfo(string mensaje)
        {
            Console.WriteLine($"INFO: {DateTime.Now} {mensaje}");
        }

        void ILog.LogWarning(string mensaje)
        {
            Console.WriteLine($"WARNING: {DateTime.Now} {mensaje}");
        }

        void ILog.LogError(string mensaje)
        {
            Console.WriteLine($"ERROR: {DateTime.Now} {mensaje}");
        }
    }
}