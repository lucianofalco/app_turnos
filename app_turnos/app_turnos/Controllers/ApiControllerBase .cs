using app_turnos.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace app_turnos.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected Guid IdComercio
        {
            get
            {
                var claim = User.FindFirst("IdComercio");

                if (claim == null)
                    throw new AppException("El token no contiene el comercio del usuario.");

                return Guid.Parse(claim.Value);
            }
        }

        protected Guid IdUsuario
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (claim == null)
                    throw new AppException("El token no contiene el usuario.");

                return Guid.Parse(claim.Value);
            }
        }
    }
}

