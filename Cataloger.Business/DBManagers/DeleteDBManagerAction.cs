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
    public class DeleteDBManagerRequete : Requete
    {
        public long Id { get; set; }
    }

    public class DeleteDBManagerReponse : Reponse
    {
    }

    [DeleteApi("db-managers/{id}", "Supprimer la base de données")]
    public class DeleteDBManagerAction : SecureActionBase<DeleteDBManagerRequete, DeleteDBManagerReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dbManagerRepository;

        public DeleteDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dbManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dbManagerRepository = dbManagerRepository;
        }

        public override bool VerifierPermissions(DeleteDBManagerRequete requete)
        {
            return true;
        }

        protected override DeleteDBManagerReponse ExecuterSiAutorise(DeleteDBManagerRequete requete)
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
                }

                dbManagerRepository.Supprimer(dbManager);
                this.connexion.Save();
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
