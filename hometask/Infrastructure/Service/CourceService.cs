using Domain.Modelse;

namespace Infrastructure.Service;

public class CourceService
{
    private List<Cource> cources = [];

    public List<Cource> GetCources()
    {
        return cources;
    }
    public void AddCource(Cource cource)
    {
        cources.Add(cource);
    }
    public void Update(Cource cource)
    {
        foreach (var item in cources)
        {
            if (item.Id == cource.Id)
            {
                item.Title = cource.Title;
                item.Description = cource.Description;
                item.Fee = cource.Fee;
                item.HasDiscount = cource.HasDiscount;
                return;

            }
        }

    }
    public void Delete(int id)
    {
        foreach (var item in cources)
        {
            if (item.Id == id)
            {
                cources.Remove(item);
                return;
            }
        }
    }


}
