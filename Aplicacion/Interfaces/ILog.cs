using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface ILog
    {
        public void LogInfo(string mensaje);
        public void LogWarning(string mensaje);
        public void LogError(string mensaje);
    }
}
