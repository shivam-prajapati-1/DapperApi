using DapperApi.Data.Entity;

namespace DapperApi.Data.Interface
{
    public interface ILanguage
    {
        List<Language> GetAllLanguage();
        Language GetILanguageById(int id);
        bool AddLanguage(Language language);
        bool UpdateLanguage(Language language);
        bool DeleteLanguageById(int id);
    }
}
