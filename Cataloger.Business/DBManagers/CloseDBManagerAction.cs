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
    public class CloseDBManagerRequete : Requete
    {
        public long Id { get; set; }
    }

    public class CloseDBManagerReponse : Reponse
    {
    }

    [PutApi("db-managers/{id}/closes", "Fermeture de la base de données")]
    public class CloseDBManagerAction : SecureActionBase<CloseDBManagerRequete, CloseDBManagerReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dbManagerRepository;

        public CloseDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dbManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dbManagerRepository = dbManagerRepository;
        }

        public override bool VerifierPermissions(CloseDBManagerRequete requete)
        {
            return true;
        }

        protected override CloseDBManagerReponse ExecuterSiAutorise(CloseDBManagerRequete requete)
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
                connexion.Save();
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
