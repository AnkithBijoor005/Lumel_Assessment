SELECT 
	driver_id, 
	Count(1) as total_Deliveries,
	ROUND((100 * SUM(case when delivery_status ='COMPLETED' THEN 1 ELSE 0 END))/Count(1),2) AS success_rate
FROM deliveries WITH (NOLOCK)
WHERE attempt_timestamp >='2024-09-01'
	AND attempt_timestamp <'2024-10-01'
GROUP BY driver_id
Having Count(1)>=5
	AND (1.0 * SUM(case when delivery_status='COMPLETED' THEN 1 ELSE 0 END) /Count(1))>=0.9
ORDER By success_rate DESC