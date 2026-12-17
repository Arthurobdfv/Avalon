using Avalon.Infrastructure.Repositories;
using Avalon.Shared.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalon.Infrastructure.Sqlite
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterInfraServices(this IServiceCollection collection)
        {
            collection.AddSingleton<ICharacterRepository,SqliteCharacterRepository>();
            collection.AddSingleton<IAccountRepository,SqliteAccountRepository>();
            return collection;
        }
    }
}
