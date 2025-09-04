using System.ComponentModel.DataAnnotations;

namespace ECOOMS.Models.Locations
{
    public class City
    {
        public int CityId { get; set; }
        public string CityName {  get; set; }
        public int StateId { get; set; }
    }
}
