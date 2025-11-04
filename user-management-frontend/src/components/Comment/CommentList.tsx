import React, { useEffect, useState } from "react";
import { Comment } from "../../types/comment.types.ts";
import { getAllComments, deleteComment } from "../../services/comment.service.ts";

const CommentList: React.FC = () => {
  const [comments, setComments] = useState<Comment[]>([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const data = await getAllComments();
      setComments(data);
    } catch (error) {
      console.error("Error during comment's Loading :", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const handleDelete = async (id: number) => {
    if (window.confirm("Delete this comment ?")) {
      await deleteComment(id);
      setComments(comments.filter(c => c.id !== id));
    }
  };

  if (loading) return <p>Loading...</p>;

  return (
    <div className="p-4">
      <h2 className="text-xl font-bold mb-4">List of comments</h2>
      <table className="w-full border-collapse border border-gray-300">
        <thead>
          <tr className="bg-gray-100">
            <th className="border p-2">ID</th>
            <th className="border p-2">Content</th>
            <th className="border p-2">Note</th>
            <th className="border p-2">Date</th>
            <th className="border p-2">Approuved</th>
            <th className="border p-2">Actions</th>
          </tr>
        </thead>
        <tbody>
          {comments.map((c) => (
            <tr key={c.id}>
              <td className="border p-2">{c.id}</td>
              <td className="border p-2">{c.content}</td>
              <td className="border p-2">{c.note}</td>
              <td className="border p-2">
                {new Date(c.commentDate).toLocaleString()}
              </td>
              <td className="border p-2">{c.approve ? "Oui" : "Non"}</td>
              <td className="border p-2">
                <button
                  className="bg-red-500 text-white px-2 py-1 rounded hover:bg-red-600"
                  onClick={() => handleDelete(c.id)}
                >
                  Supprimer
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default CommentList;
