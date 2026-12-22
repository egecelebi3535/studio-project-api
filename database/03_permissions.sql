-- Öğrenci katkısı: Silme ve tanım (salon, eğitmen, ders türü) yönetimi için backend rolüne eklenen yetkiler.
-- 01_schema.sql ve 02_seed.sql sonrasında Supabase SQL Editor'de postgres rolüyle bir kez çalıştırılır.
BEGIN;
-- Üye silme: üye ve üyeye bağlı aidat kayıtları silinebilir (enrollments silme yetkisi zaten vardı).
GRANT DELETE ON studio.members, studio.membership_dues TO studio_backend;
-- Salon, eğitmen ve ders türü: ekleme, ad güncelleme ve silme.
GRANT INSERT, DELETE ON studio.rooms, studio.trainers, studio.lesson_types TO studio_backend;
GRANT UPDATE (name) ON studio.rooms, studio.trainers, studio.lesson_types TO studio_backend;
GRANT USAGE, SELECT ON SEQUENCE studio.rooms_id_seq, studio.trainers_id_seq, studio.lesson_types_id_seq TO studio_backend;
-- Oturum silme (aidat silme yetkisi yukarıda membership_dues için verildi).
GRANT DELETE ON studio.sessions TO studio_backend;
COMMIT;
