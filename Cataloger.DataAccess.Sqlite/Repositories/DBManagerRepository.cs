using System;
using System.Collections.Generic;
using System.Text;
using Cataloger.Core.Entities.Categories;
using Cataloger.Core.Entities.DBManagers;
using Cataloger.Core.Repositories;
using Zzz.App.Core.AccesDonnees.Sql;
using Zzz.App.Core.AccesDonnees.Sqlite.Sql;
using Zzz.App.Core.Threading;

namespace Cataloger.DataAccess.Sqlite.Repositories
{
    public class DBManagerRepository : RepositorySqliteCRUDBase<DBManagerDb>, IDBManagerRepository
    {
        public DBManagerRepository(
            AppConnexion connexion,
            IDbObjectProvider dbObjectProvider,
            ISqlProvider sqlProvider,
            ICancellationTokenProvider cancellationTokenProvider
        ) : base(connexion, dbObjectProvider, sqlProvider, cancellationTokenProvider)
        {
        }
    }
}
