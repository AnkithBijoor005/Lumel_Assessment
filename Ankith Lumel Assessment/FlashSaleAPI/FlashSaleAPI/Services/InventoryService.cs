using System.Collections.Concurrent;
using FlashSaleAPI.Models;

namespace FlashSaleAPI.Services
{
    public class InventoryService
    {
        private int _inventory;
        private readonly object _lock = new();

        private readonly ConcurrentDictionary<string, Reservation> _reservations = new();
        private readonly Queue<string> _waitlist = new();

        public void Initialize(int count)
        {
            lock (_lock)
            {
                _inventory = count;
                _reservations.Clear();
                _waitlist.Clear();
            }
        }

        public object Reserve(string userId)
        {
            lock (_lock)
            {
                CleanupExpired();

                if (_reservations.Values.Any(r => r.UserId == userId))
                {
                    return new { status = 409, message = "Already reserved" };
                }

                if (_inventory > 0)
                {
                    _inventory--;

                    var reservation = new Reservation
                    {
                        ReservationId = Guid.NewGuid().ToString(),
                        UserId = userId,
                        ExpiresAt = DateTime.UtcNow.AddMinutes(5)
                    };

                    _reservations[reservation.ReservationId] = reservation;

                    return new
                    {
                        status = 201,
                        reservation_id = reservation.ReservationId,
                        expires_at = reservation.ExpiresAt
                    };
                }

                _waitlist.Enqueue(userId);

                return new
                {
                    status = 202,
                    message = "Added to waitlist",
                    waitlist_position = _waitlist.Count
                };
            }
        }

        public object GetStatus()
        {
            lock (_lock)
            {
                CleanupExpired();

                return new
                {
                    available_inventory = _inventory,
                    waitlist_size = _waitlist.Count
                };
            }
        }

        private void CleanupExpired()
        {
            var expired = _reservations
                .Where(x => x.Value.ExpiresAt <= DateTime.UtcNow)
                .Select(x => x.Key)
                .ToList();

            foreach (var key in expired)
            {
                _reservations.TryRemove(key, out _);
                _inventory++;
            }
        }
    }
}