
using BaseWinform.AccesAction;
using Cataloger.Core.Entities.DBManagers.Dto;

namespace Cataloger.Services
{
    public class DataSharedService : PresenterDirectAccessAction
    {
        public string DataSource {
            get => _dataSource;
            set => _dataSource = value;
        }

        public IEnumerable<DBManagerDto>? DBManagers {
            get => _dbManagers;
            set => _dbManagers = value;
        }

        private static string _dataSource = string.Empty;
        private static IEnumerable<DBManagerDto>? _dbManagers = null;

        public DataSharedService() { }

    }
}
