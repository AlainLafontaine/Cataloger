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
    public class ModifyDBManagerRequete : Requete
    {
        public long Id { get; set; }

        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    public class ModifyDBManagerReponse : Reponse
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    [PutApi("db-managers/{id}", "Modifier la base de données")]
    public class ModifyDBManagerAction : SecureActionBase<ModifyDBManagerRequete, ModifyDBManagerReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dbManagerRepository;

        public ModifyDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dbManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dbManagerRepository = dbManagerRepository;
        }

        public override bool VerifierPermissions(ModifyDBManagerRequete requete)
        {
            return true;
        }

        protected override ModifyDBManagerReponse ExecuterSiAutorise(ModifyDBManagerRequete requete)
        {
            var reponse = this.CreerReponse();

            if (requete.Id == default)
            {
                reponse.AddMsg(new BadRequestHttpActionMessage("Id est obligatoire"));
                return reponse;
            }

            if (requete.DBManager == null)
            {
                reponse.AddMsg(new BadRequestHttpActionMessage("DBManager est obligatoire"));
                return reponse;
            }

            reponse.AddMsg(this.ValiderEntite(requete.DBManager));

            if (reponse.EstEchec)
            {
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

                dbManagerRepository.Modifier(requete.DBManager);
                this.connexion.Save();
                reponse.DBManager = requete.DBManager;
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
