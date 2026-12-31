using BaseWinform.AccesAction;
using Cataloger.Core.Entities.SystemsParameters.Dto;

namespace Cataloger.Services
{
    public class DBManagerService : PresenterDirectAccessAction
    {
        public DBManagerService() { }

        public bool NewDataBase(string dataSource, bool displayMsg = false)
        {
            bool success = false;

            if (System.Diagnostics.Debugger.IsAttached) System.Diagnostics.Debugger.Break();
            post<SystemParameterDto>("new-databases", null, out _,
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
