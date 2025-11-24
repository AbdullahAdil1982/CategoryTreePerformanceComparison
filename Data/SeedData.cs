using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_1.Models;

namespace Task_1.Data
{
    public static class SeedData
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Categories.Any()) return;

            var root = new Category { Name = "Electronics" };
            db.Categories.Add(root);
            db.SaveChanges();

            for (int i = 1; i <= 5; i++)
            {
                var lvl1 = new Category { Name = $"Category L1-{i}", ParentId = root.Id };
                db.Categories.Add(lvl1);
                db.SaveChanges();

                for (int j = 1; j <= 5; j++)
                {
                    var lvl2 = new Category { Name = $"Category L2-{i}-{j}", ParentId = lvl1.Id };
                    db.Categories.Add(lvl2);
                    db.SaveChanges();

                    for (int k = 1; k <= 5; k++)
                    {
                        var lvl3 = new Category { Name = $"Category L3-{i}-{j}-{k}", ParentId = lvl2.Id };
                        db.Categories.Add(lvl3);
                        db.SaveChanges();

                        for (int m = 1; m <= 5; m++)
                        {
                            var lvl4 = new Category { Name = $"Category L4-{i}-{j}-{k}-{m}", ParentId = lvl3.Id };
                            db.Categories.Add(lvl4);
                        }
                        db.SaveChanges();
                    }
                }
            }
        }
    }
}
