CREATE TABLE policy_enrollments (
    id SERIAL PRIMARY KEY,
    user_id INT NOT NULL,
    policy_id INT NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Pending',
    requested_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    approved_at TIMESTAMP,
    UNIQUE(user_id, policy_id)
);