using BaseWinform.AccesAction;
using Cataloger.Core.Entities.DBManagers.Dto;

namespace Cataloger.Services
{
    public class DBManagerService : PresenterDirectAccessAction
    {
        private readonly DataSharedService dataSharedService;

        public DBManagerService(DataSharedService dataSharedService)
        {
            this.dataSharedService = dataSharedService;
        }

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

                    if (dataSharedService.DBManagers is null) dataSharedService.DBManagers = new List<DBManagerDto>();

                    dataSharedService.DBManagers!.Add(dto!);
                    return displayMsg;
                }
            );
            return success;
        }
    }
}
