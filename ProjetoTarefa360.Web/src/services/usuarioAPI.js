import { HTTPClient } from "./client";

const UsuarioAPI = {
  async obterAsync(usuarioId) {
    try {
      const response = await HTTPClient.get(`/api/Usuario/Obter/${usuarioId}`);
      return response.data;
    } catch (error) {
      console.error("Erro ao obter usuário:", error);
      throw error;
    }
  },

  async ListarAsync(ativos) {
    try {
      const response = await HTTPClient.get(
        `/api/Usuario/Listar?ativos=${ativos}`,
      );
      return response.data;
    } catch (error) {
      console.error("Erro ao listar usuários:", error);
      throw error;
    }
  },

  async criarAsync(nome, email, senha, tipoUsuarioId) {
    try {
      const usuarioCriar = await HTTPClient.post("/api/Usuario", {
        tipo: tipoUsuarioId, 
        nome,
        email,
        senha,
      });
      return usuarioCriar.data;
    } catch (error) {
      console.error("Erro ao criar usuário:", error);
      throw error;
    }
  },
  async atualizarAsync(usuarioId, nome, email, tipoUsuarioId) {
    try {
      const usuario = {
        id: usuarioId,
        nome: nome,
        email: email,
        tipo: tipoUsuarioId,
      };
      const usuarioAtualizar = await HTTPClient.put(`/api/Usuario/Atualizar`, usuario);
      return usuarioAtualizar.data;
    } catch (error) {
      console.error("Erro ao atualizar usuário:", error);
      throw error;
    }
  },

  async deletarAsync(usuarioId) {
    try {
      const response = await HTTPClient.delete(
        `/api/Usuario/Delete/${usuarioId}`,
      );
      return response.data;
    } catch (error) {
      console.error("Erro ao deletar usuário:", error);
      throw error;
    }
  },

  async listarTodosTiposDeUsuarioAsync() {
    try {
      const response = await HTTPClient.get(`/api/Usuario/ListarTiposUsuario`);
      return response.data;
    } catch (error) {
      console.error("Erro ao listar tipos de usuário:", error);
      throw error;
    }
  },
  async alterarSenhaAsync(usuarioId, novaSenha) {
    try {
      const usuarioNovaSenha = {
        id: usuarioId,
        novaSenha: novaSenha,
      };
      const response = await HTTPClient.put(
        `/api/Usuario/AlterarSenha/${usuarioId}`,
        usuarioNovaSenha,
      );
      return response.data;
    } catch (error) {
      console.error("Erro ao alterar senha do usuário:", error);
      throw error;
    }
  },
};

export default UsuarioAPI;
