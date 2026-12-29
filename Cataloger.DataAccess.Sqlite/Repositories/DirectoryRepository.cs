using Cataloger.Core.Entities.Directories;
using Cataloger.Core.Repositories;
using Zzz.App.Core.AccesDonnees.Sql;
using Zzz.App.Core.AccesDonnees.Sqlite.Sql;
using Zzz.App.Core.Threading;

namespace Cataloger.DataAccess.Sqlite.Repositories
{
    public class DirectoryRepository : RepositorySqliteCRUDBase<DirectoryDb>, IDirectoryRepository
    {
        public DirectoryRepository(
            AppConnexion connexion,
            IDbObjectProvider dbObjectProvider,
            ISqlProvider sqlProvider,
            ICancellationTokenProvider cancellationTokenProvider
        ) : base(connexion, dbObjectProvider, sqlProvider, cancellationTokenProvider)
        {
        }
    }
}
