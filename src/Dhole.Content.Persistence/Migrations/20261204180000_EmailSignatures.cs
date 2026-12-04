using Dhole.Content.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Dhole.Content.Persistence.Migrations;

[DbContext(typeof(ServiceDbContext))]
[Migration("20261204180000_EmailSignatures")]
public sealed class EmailSignatures : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
CREATE TABLE content.email_signatures (
    id uuid PRIMARY KEY,
    name varchar(100) NOT NULL,
    surname varchar(100) NOT NULL,
    job varchar(100) NOT NULL,
    email varchar(120) NOT NULL,
    phone varchar(40) NOT NULL,
    ext varchar(12) NOT NULL,
    alt varchar(40) NOT NULL,
    template_version varchar(32) NOT NULL,
    revision integer NOT NULL CHECK (revision > 0),
    created_at_utc timestamptz NOT NULL,
    created_by text,
    updated_at_utc timestamptz,
    updated_by text,
    is_deleted boolean NOT NULL DEFAULT false,
    deleted_at_utc timestamptz,
    deleted_by text
);
CREATE INDEX ix_email_signatures_name_surname ON content.email_signatures(name, surname) WHERE is_deleted = false;
""");
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("DROP TABLE content.email_signatures;");
}
