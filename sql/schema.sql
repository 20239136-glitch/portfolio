CREATE SCHEMA IF NOT EXISTS portfolio;

CREATE TABLE portfolio.course
(
    course_id BIGINT GENERATED ALWAYS AS IDENTITY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL,
    description TEXT,

    CONSTRAINT pk_course PRIMARY KEY (course_id),
    CONSTRAINT uq_course_code UNIQUE (code),
    CONSTRAINT ck_course_code CHECK (length(trim(code)) >= 2),
    CONSTRAINT ck_course_name CHECK (length(trim(name)) >= 2)
);

CREATE TABLE portfolio.project
(
    project_id BIGINT GENERATED ALWAYS AS IDENTITY,
    course_id BIGINT NOT NULL,
    title VARCHAR(150) NOT NULL,
    description TEXT,
    technologies VARCHAR(250),
    video_url VARCHAR(500),

    CONSTRAINT pk_project PRIMARY KEY (project_id),
    CONSTRAINT fk_project_course
        FOREIGN KEY (course_id)
        REFERENCES portfolio.course(course_id)
        ON DELETE CASCADE,
    CONSTRAINT ck_project_title
        CHECK (length(trim(title)) >= 2)
);

CREATE TABLE portfolio.project_image
(
    project_image_id BIGINT GENERATED ALWAYS AS IDENTITY,
    project_id BIGINT NOT NULL,
    image_url VARCHAR(500) NOT NULL,
    caption VARCHAR(150),

    CONSTRAINT pk_project_image PRIMARY KEY (project_image_id),
    CONSTRAINT fk_project_image_project
        FOREIGN KEY (project_id)
        REFERENCES portfolio.project(project_id)
        ON DELETE CASCADE,
    CONSTRAINT uq_project_image_url
        UNIQUE (project_id, image_url),
    CONSTRAINT ck_project_image_url
        CHECK (length(trim(image_url)) >= 10)
);
```