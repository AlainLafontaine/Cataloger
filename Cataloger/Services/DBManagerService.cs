using BaseWinform.AccesAction;
using Cataloger.Core.Entities.DBManagers.Dto;

namespace Cataloger.Services
{
    public class DBManagerService : PresenterDirectAccessAction
    {
        public DBManagerService() { }

        public IEnumerable<DBManagerDto>? GetListDBManager()
        {
            IEnumerable<DBManagerDto>? dtos = null;

            get("db-managers", out dtos);
            return dtos!;
        }


        public bool NewDataBase(string dataSource, bool displayMsg = false)
        {
            bool success = false;
            DBManagerDto dBManager = new();

            dBManager.DataSource = dataSource;
            dBManager.Name = Path.GetFileName(dataSource).Split('.')[0];
            dBManager.Actif = false;

            post<DBManagerDto>("new-databases", dBManager, out _,
                Succes: (dto) =>
                {
                    success = true;
                    return displayMsg;
                }
            );
            return success;
        }
    }
}
