using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using BWS.PropertyManagement.DataAccess;

namespace BWS.PropertyManagement.Migrations
{
    [DbContext(typeof(PropertyManagementDBContext))]
    [Migration("20170313134834_v1")]
    partial class v1
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "1.1.1");

            modelBuilder.Entity("Pitstop.PropertyManagementAPI.Model.Property", b =>
                {
                    b.Property<string>("PropertyId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AccountNumber");

                    b.Property<string>("Address");

                    b.Property<string>("City");

                    b.Property<string>("Name");

                    b.Property<string>("PostalCode");

                    b.Property<string>("BldgSize");

                    b.Property<string>("Status");

                    b.HasKey("PropertyId");

                    b.ToTable("Property");
                });
        }
    }
}
