-- Insert courses
INSERT INTO portfolio.course (code, name, description)
VALUES
  ('PROG101', 'Introduction to Programming', 'Fundamentals of programming with C# and object-oriented design.'),
  ('WEB101', 'Web Development Fundamentals', 'Building responsive websites with HTML, CSS, and JavaScript.'),
  ('DB101', 'Database Systems', 'Database design, SQL, and optimization techniques.')
ON CONFLICT (code) DO NOTHING;

-- Insert projects
INSERT INTO portfolio.project (course_id, title, description, technologies, video_url)
SELECT c.course_id, t.title, t.description, t.technologies, t.video_url
FROM (
  VALUES
    ('PROG101', 'Console Banking Application', 'A complete banking system with account management, transactions, and reporting features built as a console application.', 'C#, .NET 10, Object-Oriented Design', NULL::VARCHAR),
    ('WEB101', 'Portfolio Website', 'A personal portfolio website built with ASP.NET Core MVC showcasing projects and coursework.', 'ASP.NET Core MVC, HTML5, CSS3, Bootstrap, JavaScript', NULL::VARCHAR),
    ('DB101', 'E-Commerce Database System', 'Designed and implemented a normalized database schema for an e-commerce platform with relational integrity.', 'PostgreSQL, SQL, Entity Relationship Diagrams', NULL::VARCHAR)
) AS t(code, title, description, technologies, video_url)
JOIN portfolio.course c ON c.code = t.code
WHERE NOT EXISTS (SELECT 1 FROM portfolio.project WHERE title = t.title);

-- Insert images for Banking Application
INSERT INTO portfolio.project_image (project_id, image_url, caption)
SELECT p.project_id, 'https://images.unsplash.com/photo-1454165804606-c3d57bc86b40?w=500&h=400', 'Banking System Console Interface'
FROM portfolio.project p
WHERE p.title = 'Console Banking Application'
AND NOT EXISTS (SELECT 1 FROM portfolio.project_image WHERE project_id = p.project_id AND image_url = 'https://images.unsplash.com/photo-1454165804606-c3d57bc86b40?w=500&h=400');

-- Insert images for Portfolio Website
INSERT INTO portfolio.project_image (project_id, image_url, caption)
SELECT p.project_id, 'https://images.unsplash.com/photo-1517694712202-14dd9538aa97?w=500&h=400', 'Portfolio Website Design'
FROM portfolio.project p
WHERE p.title = 'Portfolio Website'
AND NOT EXISTS (SELECT 1 FROM portfolio.project_image WHERE project_id = p.project_id AND image_url = 'https://images.unsplash.com/photo-1517694712202-14dd9538aa97?w=500&h=400');

-- Insert images for E-Commerce Database
INSERT INTO portfolio.project_image (project_id, image_url, caption)
SELECT p.project_id, 'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=500&h=400', 'Database Architecture Diagram'
FROM portfolio.project p
WHERE p.title = 'E-Commerce Database System'
AND NOT EXISTS (SELECT 1 FROM portfolio.project_image WHERE project_id = p.project_id AND image_url = 'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=500&h=400');
