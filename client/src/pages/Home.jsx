import React, { useEffect, useState } from "react";
import axios from "axios";

const Home = () => {
  const [blogs, setBlogs] = useState([]);

  const fetchBlogs = async () => {
    try {
      const response = await axios.get("http://localhost:5000/api/Blog");
      setBlogs(response.data);
    } catch (error) {
      console.error("Lỗi khi lấy dữ liệu blog:", error);
    }
  };

  useEffect(() => {
    fetchBlogs();
  }, []);

  return (
    <div style={{ maxWidth: "800px", margin: "0 auto", padding: "20px" }}>
      <h1>Danh sách Blog</h1>
      {blogs.length === 0 ? (
        <p>Chưa có blog nào</p>
      ) : (
        blogs.map((blog) => (
          <div
            key={blog.id}
            style={{
              border: "1px solid #ccc",
              borderRadius: "8px",
              padding: "15px",
              marginBottom: "20px",
            }}
          >
            {blog.imageUrl && (
              <img
                src={`http://localhost:5000${blog.imageUrl}`}
                alt={blog.title}
                style={{
                  width: "100%",
                  maxHeight: "300px",
                  objectFit: "cover",
                  borderRadius: "8px",
                  marginBottom: "10px",
                }}
              />
            )}
            <h2>{blog.title}</h2>
            <p className="text-gray-500">
              <strong>Tác giả:</strong> {blog.author}
            </p>
            <p>
              <strong>Nội dung:</strong> {blog.content}
            </p>
            <p style={{ fontSize: "12px", color: "gray" }}>
              Ngày tạo: {new Date(blog.createdAt).toLocaleString("vi-VN")}
            </p>
          </div>
        ))
      )}
    </div>
  );
};

export default Home;
