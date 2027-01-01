#if __INCLUS_THIS_ACTION__
using Cataloger.Core.Entities.DBManagers.Dto;
using Cataloger.Core.Repositories;
using Zzz.App.Core.Actions;
using Zzz.App.Core.Actions.Http;
using Zzz.App.Core.Entites;
using Zzz.App.Core.Logging;
using Zzz.App.Core.Securite;

namespace Cataloger.Business.DBManagers
{
    public class GetDBManagerRequete : Requete
    {
        public long Id { get; set; }
    }

    public class GetDBManagerReponse : Reponse
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    [GetApi("db-managers/{id}", "Obtenir la base de données")]
    public class GetDBManagerAction : SecureActionBase<GetDBManagerRequete, GetDBManagerReponse>
    {
        private readonly IDBManagerRepository dbManagerRepository;

        public GetDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IDBManagerRepository dbManagerRepository
        ) : base(logger, gs)
        {
            this.dbManagerRepository = dbManagerRepository;
        }

        public override bool VerifierPermissions(GetDBManagerRequete requete)
        {
            return true;
        }

        protected override GetDBManagerReponse ExecuterSiAutorise(GetDBManagerRequete requete)
        {
            var reponse = this.CreerReponse();

            if (requete.Id == default)
            {
                reponse.AddMsg(new BadRequestHttpActionMessage("Id est obligatoire"));
                return reponse;
            }

            try
            {
                reponse.DBManager = dbManagerRepository.Obtenir<DBManagerDto>(new { DBManagerId = requete.Id });
            }
            catch (Exception ex)
            {
                reponse.AddMsg(ex.Message);
            }

            return reponse;
        }
    }
}
#endif // __INCLUS_THIS_ACTION__
