import React, { useState } from "react";
import { createComment } from "../../services/comment.service.ts";
import { CreateComment } from "../../types/comment.types.ts";

const CommentForm: React.FC = () => {
  const [formData, setFormData] = useState<CreateComment>({
    content: "",
    note: 1,
    approve: false,
    userId: 0,
    event: 0,
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value, type, checked } = e.target;
    setFormData({
      ...formData,
      [name]: type === "checkbox" ? checked : value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await createComment(formData);
      alert("Commentaire ajouté avec succès !");
      setFormData({ content: "", note: 1, approve: false, userId: 0, eventId: 0 });
    } catch (error) {
      console.error("Erreur lors de la création du commentaire :", error);
      alert("Erreur lors de l'envoi du commentaire");
    }
  };

  return (
    <form onSubmit={handleSubmit} className="max-w-md mx-auto p-4 bg-white shadow rounded">
      <h2 className="text-lg font-bold mb-4">Add Comment</h2>

      <div className="mb-3">
        <label className="block font-semibold">Content :</label>
        <textarea
          name="contenu"
          value={formData.content}
          onChange={handleChange}
          className="border p-2 w-full"
          required
        />
      </div>

      <div className="mb-3">
        <label className="block font-semibold">Note :</label>
        <input
          type="number"
          name="note"
          value={formData.note}
          min={1}
          max={5}
          onChange={handleChange}
          className="border p-2 w-full"
          required
        />
      </div>

      <div className="mb-3">
        <label className="block font-semibold">Utilisateur (UserId) :</label>
        <input
          type="number"
          name="userId"
          value={formData.userId}
          onChange={handleChange}
          className="border p-2 w-full"
          required
        />
      </div>

      <div className="mb-3">
        <label className="block font-semibold">Événement (EventId) :</label>
        <input
          type="number"
          name="evenementId"
          value={formData.eventId}
          onChange={handleChange}
          className="border p-2 w-full"
          required
        />
      </div>

      <div className="mb-3 flex items-center">
        <input
          type="checkbox"
          name="approuve"
          checked={formData.approve}
          onChange={handleChange}
          className="mr-2"
        />
        <label>Approuvé</label>
      </div>

      <button
        type="submit"
        className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700"
      >
        Ajouter
      </button>
    </form>
  );
};

export default CommentForm;
