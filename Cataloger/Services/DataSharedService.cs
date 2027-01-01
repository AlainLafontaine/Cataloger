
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

        public List<DBManagerDto>? DBManagers {
            get => _dbManagers;
            set => _dbManagers = value;
        }

        private static string _dataSource = string.Empty;
        private static List<DBManagerDto>? _dbManagers = null;

        public DataSharedService() { }

    }
}
