using Femmework.API.Domain.DTO;
using Femmework.Domain.Entities;
using Femmework.Infra.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<FemmeworkContext>();

var app = builder.Build();

app.MapGet("/", () => "FemmeWork API rodando!");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- PROFISSAO ---

app.MapGet("/profissoes", async (FemmeworkContext db) =>
    await db.Profissoes
        .Select(p => new ProfissaoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            CriadoEm = p.CriadoEm
        })
        .ToListAsync());

app.MapGet("/profissoes/{id}", async (long id, FemmeworkContext db) =>
{
    var p = await db.Profissoes.FindAsync(id);
    if (p == null) return Results.NotFound();

    return Results.Ok(new ProfissaoDto
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao,
        CriadoEm = p.CriadoEm
    });
});

app.MapPost("/profissoes", async (ProfissaoRequest dto, FemmeworkContext db) =>
{
    var p = new Profissao
    {
        Nome = dto.Nome,
        Descricao = dto.Descricao
    };
    db.Profissoes.Add(p);
    await db.SaveChangesAsync();

    return Results.Created($"/profissoes/{p.Id}", new ProfissaoDto
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao,
        CriadoEm = p.CriadoEm
    });
});

app.MapPut("/profissoes/{id}", async (long id, ProfissaoRequest dto, FemmeworkContext db) =>
{
    var p = await db.Profissoes.FindAsync(id);
    if (p == null) return Results.NotFound();

    p.Nome = dto.Nome;
    p.Descricao = dto.Descricao;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/profissoes/{id}", async (long id, FemmeworkContext db) =>
{
    var p = await db.Profissoes.FindAsync(id);
    if (p == null) return Results.NotFound();

    db.Profissoes.Remove(p);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// --- PESSOA ---

app.MapGet("/pessoas", async (FemmeworkContext db) =>
    await db.Pessoas
        .Select(p => new PessoaDto
        {
            Id = p.Id,
            Nome = p.Nome,
            DataNascimento = p.DataNascimento,
            Email = p.Email,
            Telefone = p.Telefone,
            Logradouro = p.Logradouro,
            Numero = p.Numero,
            Cep = p.Cep,
            Bairro = p.Bairro,
            Cidade = p.Cidade,
            Estado = p.Estado,
            IdProfissao = p.IdProfissao,
            Cpf = p.Cpf,
            CriadoEm = p.CriadoEm
        })
        .ToListAsync());

app.MapGet("/pessoas/{id}", async (long id, FemmeworkContext db) =>
{
    var p = await db.Pessoas.FindAsync(id);
    if (p == null) return Results.NotFound();

    return Results.Ok(new PessoaDto
    {
        Id = p.Id,
        Nome = p.Nome,
        DataNascimento = p.DataNascimento,
        Email = p.Email,
        Telefone = p.Telefone,
        Logradouro = p.Logradouro,
        Numero = p.Numero,
        Cep = p.Cep,
        Bairro = p.Bairro,
        Cidade = p.Cidade,
        Estado = p.Estado,
        IdProfissao = p.IdProfissao,
        Cpf = p.Cpf,
        CriadoEm = p.CriadoEm
    });
});

app.MapPost("/pessoas", async (PessoaRequest dto, FemmeworkContext db) =>
{
    var p = new Pessoa
    {
        Nome = dto.Nome,
        DataNascimento = dto.DataNascimento,
        Email = dto.Email,
        Senha = dto.Senha,
        Telefone = dto.Telefone,
        Logradouro = dto.Logradouro,
        Numero = dto.Numero,
        Cep = dto.Cep,
        Bairro = dto.Bairro,
        Cidade = dto.Cidade,
        Estado = dto.Estado,
        IdProfissao = dto.IdProfissao,
        Cpf = dto.Cpf
    };
    db.Pessoas.Add(p);
    await db.SaveChangesAsync();

    return Results.Created($"/pessoas/{p.Id}", new PessoaDto
    {
        Id = p.Id,
        Nome = p.Nome,
        DataNascimento = p.DataNascimento,
        Email = p.Email,
        Telefone = p.Telefone,
        Logradouro = p.Logradouro,
        Numero = p.Numero,
        Cep = p.Cep,
        Bairro = p.Bairro,
        Cidade = p.Cidade,
        Estado = p.Estado,
        IdProfissao = p.IdProfissao,
        Cpf = p.Cpf,
        CriadoEm = p.CriadoEm
    });
});

app.MapPut("/pessoas/{id}", async (long id, PessoaUpdateRequest dto, FemmeworkContext db) =>
{
    var p = await db.Pessoas.FindAsync(id);
    if (p == null) return Results.NotFound();

    p.Nome = dto.Nome;
    p.DataNascimento = dto.DataNascimento;
    p.Email = dto.Email;
    if (!string.IsNullOrEmpty(dto.Senha))
        p.Senha = dto.Senha;
    p.Telefone = dto.Telefone;
    p.Logradouro = dto.Logradouro;
    p.Numero = dto.Numero;
    p.Cep = dto.Cep;
    p.Bairro = dto.Bairro;
    p.Cidade = dto.Cidade;
    p.Estado = dto.Estado;
    p.IdProfissao = dto.IdProfissao;
    p.Cpf = dto.Cpf;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/pessoas/{id}", async (long id, FemmeworkContext db) =>
{
    var p = await db.Pessoas.FindAsync(id);
    if (p == null) return Results.NotFound();

    db.Pessoas.Remove(p);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// --- SERVICO ---

app.MapGet("/servicos", async (FemmeworkContext db) =>
    await db.Servicos
        .Select(s => new ServicoDto
        {
            Id = s.Id,
            IdPessoa = s.IdPessoa,
            Name = s.Name,
            Descricao = s.Descricao,
            Ativo = s.Ativo,
            CriadoEm = s.CriadoEm
        })
        .ToListAsync());

app.MapGet("/servicos/{id}", async (long id, FemmeworkContext db) =>
{
    var s = await db.Servicos.FindAsync(id);
    if (s == null) return Results.NotFound();

    return Results.Ok(new ServicoDto
    {
        Id = s.Id,
        IdPessoa = s.IdPessoa,
        Name = s.Name,
        Descricao = s.Descricao,
        Ativo = s.Ativo,
        CriadoEm = s.CriadoEm
    });
});

app.MapPost("/servicos", async (ServicoRequest dto, FemmeworkContext db) =>
{
    var s = new Servico
    {
        IdPessoa = dto.IdPessoa,
        Name = dto.Name,
        Descricao = dto.Descricao,
        Ativo = dto.Ativo
    };
    db.Servicos.Add(s);
    await db.SaveChangesAsync();

    return Results.Created($"/servicos/{s.Id}", new ServicoDto
    {
        Id = s.Id,
        IdPessoa = s.IdPessoa,
        Name = s.Name,
        Descricao = s.Descricao,
        Ativo = s.Ativo,
        CriadoEm = s.CriadoEm
    });
});

app.MapPut("/servicos/{id}", async (long id, ServicoUpdateRequest dto, FemmeworkContext db) =>
{
    var s = await db.Servicos.FindAsync(id);
    if (s == null) return Results.NotFound();

    s.Name = dto.Name;
    s.Descricao = dto.Descricao;
    s.Ativo = dto.Ativo;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/servicos/{id}", async (long id, FemmeworkContext db) =>
{
    var s = await db.Servicos.FindAsync(id);
    if (s == null) return Results.NotFound();

    db.Servicos.Remove(s);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// --- VALIDACAO_BIOMETRICA ---

app.MapGet("/validacoes", async (FemmeworkContext db) =>
    await db.ValidacoesBiometricas
        .Select(v => new ValidacaoBiometricaDto
        {
            Id = v.Id,
            Foto = v.Foto,
            IdPessoa = v.IdPessoa,
            Valid = v.Valid,
            CriadoEm = v.CriadoEm
        })
        .ToListAsync());

app.MapGet("/validacoes/{id}", async (long id, FemmeworkContext db) =>
{
    var v = await db.ValidacoesBiometricas.FindAsync(id);
    if (v == null) return Results.NotFound();

    return Results.Ok(new ValidacaoBiometricaDto
    {
        Id = v.Id,
        Foto = v.Foto,
        IdPessoa = v.IdPessoa,
        Valid = v.Valid,
        CriadoEm = v.CriadoEm
    });
});

app.MapPost("/validacoes", async (ValidacaoBiometricaRequest dto, FemmeworkContext db) =>
{
    var v = new ValidacaoBiometrica
    {
        Foto = dto.Foto,
        IdPessoa = dto.IdPessoa,
        Valid = dto.Valid
    };
    db.ValidacoesBiometricas.Add(v);
    await db.SaveChangesAsync();

    return Results.Created($"/validacoes/{v.Id}", new ValidacaoBiometricaDto
    {
        Id = v.Id,
        Foto = v.Foto,
        IdPessoa = v.IdPessoa,
        Valid = v.Valid,
        CriadoEm = v.CriadoEm
    });
});

app.MapPut("/validacoes/{id}", async (long id, ValidacaoBiometricaUpdateRequest dto, FemmeworkContext db) =>
{
    var v = await db.ValidacoesBiometricas.FindAsync(id);
    if (v == null) return Results.NotFound();

    v.Foto = dto.Foto;
    v.Valid = dto.Valid;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/validacoes/{id}", async (long id, FemmeworkContext db) =>
{
    var v = await db.ValidacoesBiometricas.FindAsync(id);
    if (v == null) return Results.NotFound();

    db.ValidacoesBiometricas.Remove(v);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.UseHttpsRedirection();

app.Run();