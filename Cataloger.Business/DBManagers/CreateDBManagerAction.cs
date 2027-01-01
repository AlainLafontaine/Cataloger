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
    public class CreateDBManagerRequete : Requete
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    public class CreateDBManagerReponse : Reponse
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    [PostApi("db-managers", "Crée une nouvelle base de données")]
    public class CreateDBManagerAction : SecureActionBase<CreateDBManagerRequete, CreateDBManagerReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dbManagerRepository;

        public CreateDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dbManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dbManagerRepository = dbManagerRepository;
        }

        public override bool VerifierPermissions(CreateDBManagerRequete requete)
        {
            return true;
        }

        protected override CreateDBManagerReponse ExecuterSiAutorise(CreateDBManagerRequete requete)
        {
            var reponse = this.CreerReponse();

            if (requete.DBManager == null)
            {
                reponse.AddMsg(new BadRequestHttpActionMessage("DBManager est obligatoire"));
                return reponse;
            }

/*
            string fileToCopy = AppContext.BaseDirectory + "db\\catalog.sqlite";

            File.Copy(fileToCopy, requete.DBManager.DataSource, true);
*/
            try
            {
                dbManagerRepository.Ajouter(requete.DBManager);
                connexion.Save();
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
