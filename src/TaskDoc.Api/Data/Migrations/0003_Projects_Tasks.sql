-- Projects, tasks and subtasks (docs/spec.md, section 6).
--
-- A subtask is a row in Tasks whose ParentTaskId is set. The hierarchy is exactly
-- project -> task -> subtask: a subtask cannot have subtasks of its own, and it always
-- belongs to the same project as its parent (both may be NULL for personal tasks).
-- The triggers below enforce those two rules; deleting a task deletes its subtasks.

CREATE TABLE Projects (
    Id          INTEGER PRIMARY KEY,
    Name        TEXT    NOT NULL,
    Description TEXT    NULL,
    IsArchived  INTEGER NOT NULL DEFAULT 0 CHECK (IsArchived IN (0, 1)),
    CreatedById INTEGER NOT NULL REFERENCES Users (Id),
    CreatedAt   TEXT    NOT NULL,
    UpdatedAt   TEXT    NOT NULL
);

CREATE TABLE Tasks (
    Id           INTEGER PRIMARY KEY,
    ProjectId    INTEGER NULL REFERENCES Projects (Id),                 -- NULL: personal task
    ParentTaskId INTEGER NULL REFERENCES Tasks (Id) ON DELETE CASCADE,  -- NULL: top-level task
    Title        TEXT    NOT NULL,
    Description  TEXT    NULL,
    Priority     INTEGER NOT NULL DEFAULT 0,
    StartDate    TEXT    NULL,
    DueDate      TEXT    NULL,
    SortOrder    INTEGER NOT NULL DEFAULT 0,
    CreatedById  INTEGER NOT NULL REFERENCES Users (Id),
    CreatedAt    TEXT    NOT NULL,
    UpdatedAt    TEXT    NOT NULL,
    CHECK (ParentTaskId IS NULL OR ParentTaskId <> Id)
);

CREATE INDEX IX_Tasks_ProjectId    ON Tasks (ProjectId);
CREATE INDEX IX_Tasks_ParentTaskId ON Tasks (ParentTaskId);

CREATE TRIGGER TR_Tasks_Insert_CheckParent
BEFORE INSERT ON Tasks
WHEN NEW.ParentTaskId IS NOT NULL
BEGIN
    SELECT RAISE(ABORT, 'A subtask cannot have subtasks.')
    WHERE (SELECT ParentTaskId FROM Tasks WHERE Id = NEW.ParentTaskId) IS NOT NULL;

    SELECT RAISE(ABORT, 'A subtask must belong to the same project as its parent.')
    WHERE EXISTS (SELECT 1 FROM Tasks WHERE Id = NEW.ParentTaskId AND ProjectId IS NOT NEW.ProjectId);
END;

CREATE TRIGGER TR_Tasks_Update_CheckParent
BEFORE UPDATE OF ParentTaskId, ProjectId ON Tasks
WHEN NEW.ParentTaskId IS NOT NULL
BEGIN
    SELECT RAISE(ABORT, 'A subtask cannot have subtasks.')
    WHERE (SELECT ParentTaskId FROM Tasks WHERE Id = NEW.ParentTaskId) IS NOT NULL
       OR EXISTS (SELECT 1 FROM Tasks WHERE ParentTaskId = NEW.Id);

    SELECT RAISE(ABORT, 'A subtask must belong to the same project as its parent.')
    WHERE EXISTS (SELECT 1 FROM Tasks WHERE Id = NEW.ParentTaskId AND ProjectId IS NOT NEW.ProjectId);
END;

-- Moving a task to another project takes its subtasks with it.
CREATE TRIGGER TR_Tasks_Update_MoveSubtasks
AFTER UPDATE OF ProjectId ON Tasks
WHEN NEW.ParentTaskId IS NULL AND NEW.ProjectId IS NOT OLD.ProjectId
BEGIN
    UPDATE Tasks SET ProjectId = NEW.ProjectId WHERE ParentTaskId = NEW.Id;
END;
