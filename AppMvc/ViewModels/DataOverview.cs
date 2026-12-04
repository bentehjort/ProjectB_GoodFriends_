using Models.DTO;

namespace AppMvc.ViewModels
{
    
    public record CountryCount(string Country, int Count);
    public class DataOverview
    {
        public List<CountryCount> CountryCounts {get; set;}
        public GstUsrInfoAllDto Info { get; set; }
    }
}