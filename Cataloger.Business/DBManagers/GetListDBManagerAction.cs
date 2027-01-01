#if __INCLUS_THIS_ACTION__
using Cataloger.Core.Entities.DBManagers.Dto;
using Cataloger.Core.Repositories;
using Zzz.App.Core.Actions;
using Zzz.App.Core.Actions.Http;
using Zzz.App.Core.Donnees;
using Zzz.App.Core.Logging;
using Zzz.App.Core.Securite;

namespace Cataloger.Business.DBManagers
{
    public class GetListDBManagerRequete : Requete
    {
    }

    public class GetListDBManagerReponse : Reponse
    {
        [HttpBody]
        public IEnumerable<DBManagerDto> DBManagers { get; set; } = default(IEnumerable<DBManagerDto>)!;
    }

    [GetApi("db-managers", "Obtenir la liste des base de données")]
    public class GetListDBManagerAction : SecureActionBase<GetListDBManagerRequete, GetListDBManagerReponse>
    {
        private readonly IConnexion connexion;
        private readonly IDBManagerRepository dBManagerRepository;

        public GetListDBManagerAction(
            ILogger logger,
            IGestionnaireSecurite gs,
            IConnexion connexion,
            IDBManagerRepository dBManagerRepository
        ) : base(logger, gs)
        {
            this.connexion = connexion;
            this.dBManagerRepository = dBManagerRepository;
        }

        public override bool VerifierPermissions(GetListDBManagerRequete requete)
        {
            return true;
        }

        protected override GetListDBManagerReponse ExecuterSiAutorise(GetListDBManagerRequete requete)
        {
            var reponse = this.CreerReponse();
            reponse.DBManagers = dBManagerRepository.ObtenirListe<DBManagerDto>();
            return reponse;
        }
    }
}
#endif // __INCLUS_THIS_ACTION__
