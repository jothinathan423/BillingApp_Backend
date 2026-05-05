using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using BillingApp_Backend.Entity.ResponseModels;
using BillingApp_Backend.Bussiness.Infrastructure.AutoMapper;
using Microsoft.OpenApi.Models;
using AutoMapper;
using System.Text.Json;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Bussiness.Infrastructure.Hashing;
using BillingApp_Backend.Bussiness.Infrastructure.JWT;
using BillingApp_Backend.Bussiness.Services.ServiceImplementations;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Data.Repositories.RepoImplementations;
using BillingApp_Backend.Data.Database;

namespace BillingApp_Backend.Api.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection DatabaseConnection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BillingAppContext>(x => x.UseSqlServer(configuration.GetConnectionString("DatabaseCon")));
            services.AddScoped<DbContext, BillingAppContext>();

            return services;
        }
        public static IServiceCollection RegisterFluentValidation(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();
            services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());

            return services;
        }

        public static IServiceCollection RegisterLogger(this IServiceCollection services, IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration().MinimumLevel.Information()
                .WriteTo.File(configuration.GetValue<string>("SeriLogger:FilePath"), rollingInterval: RollingInterval.Day).CreateLogger();

            return services;
        }
        public static IServiceCollection RegisterAllServices(this IServiceCollection services, IConfiguration config)
        {
            #region infrastructure
            var _config = new MapperConfiguration(cfg => cfg.AddProfile(new BillingMapperProfile(config)));
            //services.AddAutoMapper(typeof(BillingMapperProfile));
            services.AddSingleton(_config.CreateMapper());
            services.AddScoped<IJwtUtils, JwtUtils>();
            services.AddScoped<IBcryptPassword, BcryptPassword>();

            #endregion

            #region Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<IAppUserService, AppUserService>();
            services.AddScoped<IMenuItemService, MenuItemService>();
            services.AddScoped<IBillingService, BillingService>();
            services.AddScoped<IOrderService, OrderService>();

            #endregion

            #region Repositories
            services.AddScoped<IAppUserRepo, AppUserRepo>();
            services.AddScoped<IExternalApiLogRepo, ExternalApiLogRepo>();
            services.AddScoped<IAppRoleRepo, AppRoleRepo>();
            services.AddScoped<IMenuItemRepo, MenuItemRepo>();
            services.AddScoped<IOrganizationRepo, OrganizationRepo>();
            services.AddScoped<ICategoryRepo, CategoryRepo>();
            services.AddScoped<ISubscriptionRepo, SubscriptionRepo>();
            services.AddScoped<IDocumentRepo, DocumentRepo>();
            services.AddScoped<IBillingRepo, BillingRepo>();
            services.AddScoped<IOrderRepo, OrderRepo>();


            #endregion

            return services;
        }

        public static IServiceCollection RegisterJWTAuthentication(this IServiceCollection services, IConfiguration config)
        {
            services.AddAuthentication(item =>
            {
                item.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                item.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                item.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {

                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.GetValue<string>("JWT:JwtSignature"))),
                    //ValidIssuer = config.GetValue<string>("JWT:Issuer"),
                    //ValidAudience = config.GetValue<string>("JWT:Audience")
                };
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        context.NoResult();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        var result = JsonSerializer.Serialize(new GenericAPIResponse<string>().Unauthorized(), new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        });
                        return context.Response.WriteAsync(result);
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        var result = JsonSerializer.Serialize(new GenericAPIResponse<string>().Unauthorized(), new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        });
                        return context.Response.WriteAsync(result);
                    },
                    OnForbidden = context =>
                    {
                        context.NoResult();
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        var result = JsonSerializer.Serialize(new GenericAPIResponse<string>().Forbidden(), new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        });
                        return context.Response.WriteAsync(result);
                    },

                };

            });


            return services;
        }
        public static IServiceCollection ConfigureAuthSwaggerGen(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "pls enter the Token",
                    In = ParameterLocation.Header,
                    Name = "Authorization",
                    Scheme = "Bearer",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new List<string>()
                    }
                });
            });
            return services;
        }

        public static IServiceCollection ConfigureCutomCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(x =>
                {
                    x.AllowAnyOrigin()
                     .AllowAnyMethod()
                     .AllowAnyHeader();
                });
            });
            return services;
        }
    }
}
