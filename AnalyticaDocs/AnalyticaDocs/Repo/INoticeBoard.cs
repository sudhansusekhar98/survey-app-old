using AnalyticaDocs.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnalyticaDocs.Repo
{
    public interface INoticeBoard
    {
        Task<List<NoticeBoardModel>> GetActiveNotices();
        Task<List<NoticeBoardModel>> GetAllNotices();
        Task<NoticeBoardModel?> GetNoticeByID(int noticeID);
        Task<int> InsertNotice(NoticeBoardModel notice);
        Task<NoticeOperationResult> UpdateNotice(NoticeBoardModel notice, int updaterUserID);
        Task<NoticeOperationResult> DeleteNotice(int noticeID, int deleterUserID);
        Task<List<NoticeBoardModel>> GetRecentNotices(int topCount = 5);
    }
}
