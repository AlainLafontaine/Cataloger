#if __INCLUS_THIS_ACTION__
using Cataloger.Core.Entities.DBManagers.Dto;
using Cataloger.Core.Repositories;
using Zzz.App.Core.Actions;
using Zzz.App.Core.Actions.Http;
using Zzz.App.Core.Donnees;
using Zzz.App.Core.Entites;
using Zzz.App.Core.Logging;
using Zzz.App.Core.Securite;

namespace Cataloger.Business.DBManagers
{
    public class OpenDBManagerRequete : Requete
    {
        public long Id { get; set; }
    }

    public class OpenDBManagerReponse : Reponse
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    [PutApi("db-managers/{id}/opens", "Ouverture de la base de données")]
    public class OpenDBManagerAction : SecureActionBase<OpenDBManagerRequete, OpenDBManagerReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dbManagerRepository;

        public OpenDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dbManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dbManagerRepository = dbManagerRepository;
        }

        public override bool VerifierPermissions(OpenDBManagerRequete requete)
        {
            return true;
        }

        protected override OpenDBManagerReponse ExecuterSiAutorise(OpenDBManagerRequete requete)
        {
            var reponse = this.CreerReponse();

            if (requete.Id == default)
            {
                reponse.AddMsg(new BadRequestHttpActionMessage("Id est obligatoire"));
                return reponse;
            }

            try
            {
                DBManagerDto dbManager = dbManagerRepository.Obtenir<DBManagerDto>(new { DBManagerId = requete.Id });

                if (dbManager == null)
                {
                    reponse.AddMsg(new BadRequestHttpActionMessage("L'enregistrement n'existe pas"));
                    return reponse;
                }

                dbManager.Actif = false;
                dbManagerRepository.Modifier(dbManager);
                reponse.DBManager = dbManager;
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
