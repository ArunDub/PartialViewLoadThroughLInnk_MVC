namespace WebApplication4.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class init : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ModelOneModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Description = c.String(nullable: false),
                        Code = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ModelTwoModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Description = c.String(nullable: false),
                        Type = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PrimaryModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Length = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Width = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RequiredModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocumentName = c.String(),
                        DocumentNumber = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SecondaryModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Description = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.StudentViewModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Address = c.String(nullable: false),
                        SelectedOption = c.String(),
                        ModelOne_Id = c.Int(),
                        ModelTwo_Id = c.Int(),
                        Primary_Id = c.Int(),
                        Secondary_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ModelOneModels", t => t.ModelOne_Id)
                .ForeignKey("dbo.ModelTwoModels", t => t.ModelTwo_Id)
                .ForeignKey("dbo.PrimaryModels", t => t.Primary_Id)
                .ForeignKey("dbo.SecondaryModels", t => t.Secondary_Id)
                .Index(t => t.ModelOne_Id)
                .Index(t => t.ModelTwo_Id)
                .Index(t => t.Primary_Id)
                .Index(t => t.Secondary_Id);
            
            CreateTable(
                "dbo.TertiaryModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Type = c.String(),
                        Remark = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.StudentViewModels", "Secondary_Id", "dbo.SecondaryModels");
            DropForeignKey("dbo.StudentViewModels", "Primary_Id", "dbo.PrimaryModels");
            DropForeignKey("dbo.StudentViewModels", "ModelTwo_Id", "dbo.ModelTwoModels");
            DropForeignKey("dbo.StudentViewModels", "ModelOne_Id", "dbo.ModelOneModels");
            DropIndex("dbo.StudentViewModels", new[] { "Secondary_Id" });
            DropIndex("dbo.StudentViewModels", new[] { "Primary_Id" });
            DropIndex("dbo.StudentViewModels", new[] { "ModelTwo_Id" });
            DropIndex("dbo.StudentViewModels", new[] { "ModelOne_Id" });
            DropTable("dbo.TertiaryModels");
            DropTable("dbo.StudentViewModels");
            DropTable("dbo.SecondaryModels");
            DropTable("dbo.RequiredModels");
            DropTable("dbo.PrimaryModels");
            DropTable("dbo.ModelTwoModels");
            DropTable("dbo.ModelOneModels");
        }
    }
}
