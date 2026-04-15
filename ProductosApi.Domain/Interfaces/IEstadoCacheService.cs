using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosApi.Domain.Interfaces
{
    public interface IEstadoCacheService
    {
        string GetStatusName(int status);
    }
}

