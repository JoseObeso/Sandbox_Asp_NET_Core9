using AutoMapper;
using ManejoPresupuesto.Models;

namespace ManejoPresupuesto.Servicios
{
    public class AutoMapperprofiles: Profile
    {

        public AutoMapperprofiles()
        {

            CreateMap<Cuenta, CuentaCreacionViewModel>();



        }


    }
}
