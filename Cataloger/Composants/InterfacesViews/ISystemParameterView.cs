
using Cataloger.Core.Entities.SystemsParameters.Dto;

namespace Cataloger.Composants.InterfacesViews
{
    public interface ISystemParameterView : ICatalogerView
    {
        // ---------------------------------------------------
        // --- Liste à charger                             ---
        // ---------------------------------------------------
        
        void LoadSkinStyles(IEnumerable<SystemParameterDto> skinStyles, SystemParameterDto skinStyleActif);

        // ---------------------------------------------------
        // --- Propriétés                                  ---
        // ---------------------------------------------------
        
        SystemParameterDto? SkinStyleActif { get; set;  }

        // ---------------------------------------------------
        // --- Les évênements                              ---
        // ---------------------------------------------------

        event EventHandler? OnSkinStyleChanged;
    }
}
