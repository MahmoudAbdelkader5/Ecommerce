using Core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraStructure.Data.config
{
    public class CategoryConfg : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.name).IsRequired().HasMaxLength(30);
            builder.HasData(
                new Category { Id = 1, name = "test", description = "test" },
                new Category { Id = 2, name = "Books", description = "All kinds of books" },
                new Category { Id = 3, name = "Electronics", description = "Gadgets and devices" },
                new Category { Id = 4, name = "Clothing", description = "Apparel and accessories" }
            );
        }
    }
}
