using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoloSafe.Application.Features.Devices.Commands.Provision
{
    public class GenerateProvisionTokenCommandValidator : AbstractValidator<GenerateProvisionTokenCommand>
    {
        public GenerateProvisionTokenCommandValidator()
        {
            RuleFor(x => x.DeviceId)
                .NotEmpty();

            RuleFor(x => x.OwnerId)
                .NotEmpty();
        }
    }
}
