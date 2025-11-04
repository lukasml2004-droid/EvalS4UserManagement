import axios from "axios";
import { Comment, CommentResponseDto, UpdateComment } from "../types/comment.types.ts";

const API_URL = "http://localhost:5000/api/comment"; // à adapter selon ton backend

export const getAllComment = async (): Promise<Comment[]> => {
  const response = await axios.get(API_URL);
  return response.data;
};

export const getCommentById = async (id: number): Promise<Comment> => {
  const response = await axios.get(`${API_URL}/${id}`);
  return response.data;
};

export const createComment = async (data: CommentResponseDto): Promise<Comment> => {
  const response = await axios.post(API_URL, data);
  return response.data;
};

export const updateComment = async (id: number, data: UpdateComment): Promise<Comment> => {
  const response = await axios.put(`${API_URL}/${id}`, data);
  return response.data;
};

export const deleteComment = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/${id}`);
};
