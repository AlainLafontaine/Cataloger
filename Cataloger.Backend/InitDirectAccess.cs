namespace Cataloger.Backend
{
    public class InitDirectAccess
    {
        public InitDirectAccess(dynamic services) {
/*
            //Mapping du type connexion
            services.AddSingleton<AppConnexion>();

            //Il est important d'ajouter la fonction pour s'assurer de retourner la meme instance que
            //ce soit pour la creation de IConnexion ou IConnexionTransaction
            services.AddSingleton<IConnexion, AppConnexion>((IServiceProvider sp) =>
            {
                return sp.GetRequiredService<AppConnexion>();
            });
            services.AddSingleton<IConnexionTransaction, AppConnexion>((IServiceProvider sp) =>
            {
                return sp.GetRequiredService<AppConnexion>();
            });
*/
        }
    }
}
