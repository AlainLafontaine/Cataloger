#if __INCLUS_THIS_ACTION__
using Cataloger.Core.Entities.DBManagers.Dto;
using Zzz.App.Core.Actions;
using Zzz.App.Core.Actions.Http;
using Zzz.App.Core.Donnees;
using Zzz.App.Core.Logging;
using Zzz.App.Core.Securite;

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

        public NewDataBaseAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion
        ) : base(logger, gs)
        {
            this.connexion = connexion;
        }

        public override bool VerifierPermissions(NewDataBaseRequete requete)
        {
            return true;
        }

        protected override NewDataBaseReponse ExecuterSiAutorise(NewDataBaseRequete requete)
        {
            var reponse = this.CreerReponse();

            return reponse;
        }
    }
}
#endif // __INCLUS_THIS_ACTION__
