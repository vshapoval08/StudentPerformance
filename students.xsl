<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:template match="/Performance">
    <html>
      <head>
        <meta charset="utf-8"/>
        <title>Успішність студентів</title>
        <style>
          body { font-family: Segoe UI, sans-serif; margin: 24px; }
          table { border-collapse: collapse; width: 100%; }
          th, td { border: 1px solid #999; padding: 6px 10px; text-align: left; vertical-align: top; }
          th { background: #e8e8e8; }
          .low { color: #c00; font-weight: bold; }
        </style>
      </head>
      <body>
        <h2>Успішність студентів</h2>
        <p>Знайдено записів: <xsl:value-of select="count(Student)"/></p>
        <table>
          <tr>
            <th>ПІ</th>
            <th>Факультет</th>
            <th>Кафедра</th>
            <th>Курс</th>
            <th>Група</th>
            <th>Форма навчання</th>
            <th>Дисципліни</th>
            <th>Середній бал</th>
          </tr>
          <xsl:apply-templates select="Student">
            <xsl:sort select="@FullName"/>
          </xsl:apply-templates>
        </table>
      </body>
    </html>
  </xsl:template>

  <xsl:template match="Student">
    <tr>
      <td><b><xsl:value-of select="@FullName"/></b></td>
      <td><xsl:value-of select="@Faculty"/></td>
      <td><xsl:value-of select="@Department"/></td>
      <td><xsl:value-of select="@Course"/></td>
      <td>
        <xsl:choose>
          <xsl:when test="@Group"><xsl:value-of select="@Group"/></xsl:when>
          <xsl:otherwise>—</xsl:otherwise>
        </xsl:choose>
      </td>
      <td>
        <xsl:choose>
          <xsl:when test="@StudyForm"><xsl:value-of select="@StudyForm"/></xsl:when>
          <xsl:otherwise>—</xsl:otherwise>
        </xsl:choose>
      </td>
      <td>
        <xsl:for-each select="Discipline">
          <div>
            <xsl:value-of select="@Name"/>
            <xsl:text> (</xsl:text>
            <xsl:value-of select="@Control"/>
            <xsl:text>): </xsl:text>
            <span>
              <xsl:if test="@Grade &lt; 60">
                <xsl:attribute name="class">low</xsl:attribute>
              </xsl:if>
              <xsl:value-of select="@Grade"/>
            </span>
          </div>
        </xsl:for-each>
      </td>
      <td>
        <xsl:if test="count(Discipline) &gt; 0">
          <xsl:value-of select="format-number(sum(Discipline/@Grade) div count(Discipline), '0.0')"/>
        </xsl:if>
      </td>
    </tr>
  </xsl:template>
</xsl:stylesheet>
