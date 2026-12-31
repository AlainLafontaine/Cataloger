#if __INCLUS_THIS_ACTION__
using Cataloger.Core.Entities.DBManagers.Dto;
using Cataloger.Core.Repositories;
using Zzz.App.Core.Actions;
using Zzz.App.Core.Actions.Http;
using Zzz.App.Core.Donnees;
using Zzz.App.Core.Logging;
using Zzz.App.Core.Securite;
using static System.Net.Mime.MediaTypeNames;

namespace Cataloger.Business.DBManagers
{
    public class NewDataBaseRequete : Requete
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;
    }

    public class NewDataBaseReponse : Reponse
    {
        [HttpBody]
        public DBManagerDto DBManager { get; set; } = default(DBManagerDto)!;

    }

    [PostApi("new-databases", "Crée une nouvelle base de données")]
    public class NewDataBaseAction : SecureActionBase<NewDataBaseRequete, NewDataBaseReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dBManagerRepository;

        public NewDataBaseAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dBManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dBManagerRepository = dBManagerRepository;
        }

        public override bool VerifierPermissions(NewDataBaseRequete requete)
        {
            return true;
        }

        protected override NewDataBaseReponse ExecuterSiAutorise(NewDataBaseRequete requete)
        {
            var reponse = this.CreerReponse();
            string fileToCopy = AppContext.BaseDirectory + "db\\catalog.sqlite";

            File.Copy(fileToCopy, requete.DBManager.DataSource, true);

            try
            {
                dBManagerRepository.Ajouter(requete.DBManager);
                connexion.Save();

                reponse.DBManager = requete.DBManager;
                reponse.Succes();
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
