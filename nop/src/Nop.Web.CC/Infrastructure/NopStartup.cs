using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;

namespace Nop.Web.CC.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // MVC-level registrations only (e.g. AutoMapper profiles, FluentValidation validators)
    }

    public void Configure(IApplicationBuilder application)
    {
        // custom middleware, if any (see §12)
    }

    public int Order => 3200; // after Nop.Services.CC
}
