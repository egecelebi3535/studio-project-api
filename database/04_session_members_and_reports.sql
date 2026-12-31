-- Öğrenci katkısı: Üye–oturum kayıtları tablosu ve aidat ödeme tarihi (tahsilat raporu için).
-- 03_permissions.sql sonrasında Supabase SQL Editor'de postgres rolüyle çalıştırılır. Tekrar çalıştırılabilir.
BEGIN;

-- 1) Hangi üye hangi oturuma katılacak? (Ders türü kaydından ayrı: belirli tarih/saatteki oturum)
CREATE TABLE IF NOT EXISTS studio.session_members (
    session_id integer NOT NULL REFERENCES studio.sessions(id),
    member_id integer NOT NULL REFERENCES studio.members(id),
    PRIMARY KEY (session_id, member_id)
);
REVOKE ALL ON studio.session_members FROM PUBLIC;
GRANT SELECT, INSERT, DELETE ON studio.session_members TO studio_backend;
ALTER TABLE studio.session_members ENABLE ROW LEVEL SECURITY;
ALTER TABLE studio.session_members FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS backend_access ON studio.session_members;
CREATE POLICY backend_access ON studio.session_members FOR ALL TO studio_backend USING (true) WITH CHECK (true);
DO $$
DECLARE api_role text;
BEGIN
    FOREACH api_role IN ARRAY ARRAY['anon','authenticated','service_role'] LOOP
        IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = api_role) THEN
            EXECUTE format('REVOKE ALL ON studio.session_members FROM %I', api_role);
        END IF;
    END LOOP;
END $$;

-- 2) Aidatın ödendiği gün: haftalık/aylık tahsilat bu tarihe göre hesaplanır.
ALTER TABLE studio.membership_dues ADD COLUMN IF NOT EXISTS paid_at date;
-- Önceden "ödendi" olan kayıtlara dönemin ilk günü yazılır.
UPDATE studio.membership_dues SET paid_at = to_date(period || '-01', 'YYYY-MM-DD') WHERE is_paid AND paid_at IS NULL;

COMMIT;
