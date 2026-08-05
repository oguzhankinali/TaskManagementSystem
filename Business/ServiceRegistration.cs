using Business.Mapping;
using FluentValidation;
using Business.Services;
using Business.ValidationRules;
using Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<ITaskService, TaskManager>();
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<TaskMappingProfile>();
            });
            services.AddValidatorsFromAssemblyContaining<TaskCreateDtoValidator>();
            return services;
        }
    }
}
