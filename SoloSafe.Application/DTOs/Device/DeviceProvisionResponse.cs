using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoloSafe.Application.DTOs.Device
{
    public record DeviceProvisionResponse(
        string Token,
        DateTime ExpiresAt
    );
}
