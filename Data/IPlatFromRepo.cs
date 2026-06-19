using System.Collections.Generic;
using PlaformSerice.Models;

namespace PlaformSerice.Data
{
    public interface IPlatFormRepo
    {
        bool SaveChange();

        IEnumerable<Platform> GetAllPlatForms();

        Platform GetPlatFormById(int id);

        void CreatePlatform(Platform platform);

    }
}