using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DeltaStock.Configs;
using DeltaStock.Models;

namespace DeltaStock.DAO
{
    public class FornecedorDAO
    {
        private readonly Conexao _conexao;

        public FornecedorDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Fornecedor> Listar()
        {
            var fornecedores = new List<Fornecedor>();

            using var conexao = _conexao.GetConnection();
            using var comando = conexao.CreateCommand();

            comando.CommandText = """
                SELECT id_forn, nome_forn, cnpj_forn, email_forn,
                       telefone_forn, endereco_forn, status_forn
                FROM Fornecedor
                ORDER BY nome_forn;
                """;

            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                fornecedores.Add(new Fornecedor
                {
                    Id = leitor.GetInt32("id_forn"),
                    Nome = leitor.GetString("nome_forn"),
                    Cnpj = leitor.GetString("cnpj_forn"),
                    Email = leitor.GetString("email_forn"),
                    Telefone = leitor.GetString("telefone_forn"),
                    Endereco = leitor.GetString("endereco_forn"),
                    Status = leitor.GetString("status_forn")
                });
            }

            return fornecedores;
        }

        public Fornecedor? BuscarPorId(int id)
        {
            using var conexao = _conexao.GetConnection();
            using var comando = conexao.CreateCommand();

            comando.CommandText = """
                SELECT id_forn, nome_forn, cnpj_forn, email_forn,
                       telefone_forn, endereco_forn, status_forn
                FROM Fornecedor
                WHERE id_forn = @id;
                """;

            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();

            if (leitor.Read())
            {
                return new Fornecedor
                {
                    Id = leitor.GetInt32("id_forn"),
                    Nome = leitor.GetString("nome_forn"),
                    Cnpj = leitor.GetString("cnpj_forn"),
                    Email = leitor.GetString("email_forn"),
                    Telefone = leitor.GetString("telefone_forn"),
                    Endereco = leitor.GetString("endereco_forn"),
                    Status = leitor.GetString("status_forn")
                };
            }

            return null;
        }

        public void Adicionar(Fornecedor fornecedor)
        {
            using var conexao = _conexao.GetConnection();
            using var comando = conexao.CreateCommand();

            comando.CommandText = """
                INSERT INTO Fornecedor
                    (nome_forn, cnpj_forn, email_forn, telefone_forn,
                     endereco_forn, status_forn)
                VALUES
                    (@nome, @cnpj, @email, @telefone, @endereco, @status);
                """;

            comando.Parameters.AddWithValue("@nome", fornecedor.Nome.Trim());
            comando.Parameters.AddWithValue("@cnpj", fornecedor.Cnpj.Trim());
            comando.Parameters.AddWithValue("@email", fornecedor.Email.Trim());
            comando.Parameters.AddWithValue("@telefone", fornecedor.Telefone.Trim());
            comando.Parameters.AddWithValue("@endereco", fornecedor.Endereco.Trim());
            comando.Parameters.AddWithValue("@status", fornecedor.Status.Trim());

            comando.ExecuteNonQuery();

            fornecedor.Id = (int)comando.LastInsertedId;
        }

        public void Atualizar(Fornecedor fornecedor)
        {
            using var conexao = _conexao.GetConnection();
            using var comando = conexao.CreateCommand();

            comando.CommandText = """
                UPDATE Fornecedor
                SET nome_forn = @nome,
                    cnpj_forn = @cnpj,
                    email_forn = @email,
                    telefone_forn = @telefone,
                    endereco_forn = @endereco,
                    status_forn = @status
                WHERE id_forn = @id;
                """;

            comando.Parameters.AddWithValue("@id", fornecedor.Id);
            comando.Parameters.AddWithValue("@nome", fornecedor.Nome.Trim());
            comando.Parameters.AddWithValue("@cnpj", fornecedor.Cnpj.Trim());
            comando.Parameters.AddWithValue("@email", fornecedor.Email.Trim());
            comando.Parameters.AddWithValue("@telefone", fornecedor.Telefone.Trim());
            comando.Parameters.AddWithValue("@endereco", fornecedor.Endereco.Trim());
            comando.Parameters.AddWithValue("@status", fornecedor.Status.Trim());

            comando.ExecuteNonQuery();
        }

        public void Remover(int id)
        {
            using var conexao = _conexao.GetConnection();
            using var comando = conexao.CreateCommand();

            comando.CommandText = """
                DELETE FROM Fornecedor
                WHERE id_forn = @id;
                """;

            comando.Parameters.AddWithValue("@id", id);

            comando.ExecuteNonQuery();
        }
    }
}
